


    LiFx::registerCallback($LiFx::hooks::onInitServerDBChangesCallbacks, effectstable, RPCLiF);
    LiFx::registerCallback($LiFx::hooks::onInitServerDBChangesCallbacks, VilleinRecipe, RPCLiF);
    LiFx::registerCallback($LiFx::hooks::onInitServerDBChangesCallbacks, outfitnames, RPCLiF);


// Recipes
       //Crafting Outfit Updates
  function RPCLiF::VilleinRecipe() {
                               //dbi.upd    ("INSERT IGNORE INTO `recipe` VALUES (ID,        name,                   description, startingtoolID, skilltypeID, skillLvL, ResultObjectTypeID, SkillDepends, Quantity, Autorepeat, isBlueprint, ImagePath)
    dbi.Select(RPCLiF, "VilleinRequirements","INSERT IGNORE INTO `recipe` VALUES (NULL, 'Leatherworking Outfit', 'Raises Leatherworking Skills',     295,            25,         60,            1580,           50,        1,        0,          0,      'art\\\\2D\\\\Items\\\\villein_clothes.png') RETURNING ID");
  }
  function RPCLiF::VilleinRequirements(%this, %resultSet) {
    if(%resultSet.ok() && %resultSet.nextRecord()) {
      %lastInsert = %resultSet.getFieldValue("ID");
    //dbi.update("INSERT IGNORE INTO `recipe_requirement` VALUES (RecipeID,            MaterialObjectTypeID, Quality, Influence, Quantity, IsRegionalItemRequired)
      dbi.Update("INSERT IGNORE INTO `recipe_requirement` VALUES (NULL, " @ %lastInsert @ ",  295,                  0,       10,         40,       0)");
      dbi.Update("INSERT IGNORE INTO `recipe_requirement` VALUES (NULL, " @ %lastInsert @ ",  424,                   0,       10,        2,       0)");
      dbi.Update("INSERT IGNORE INTO `recipe_requirement` VALUES (NULL, " @ %lastInsert @ ",  266,                  0,       10,         2,       0)");
      dbi.Update("INSERT IGNORE INTO `recipe_requirement` VALUES (NULL, " @ %lastInsert @ ",  260,                  0,       10,          5,       0)");
      dbi.Update("INSERT IGNORE INTO `recipe_requirement` VALUES (NULL, " @ %lastInsert @ ",  261,                  0,       10,          5,       0)");
    }
    dbi.remove(%resultSet);
    %resultSet.delete();
  }
  function RPCLiF::effectstable() {
    //changing secondary armor effects to other things
    dbi.Update("UPDATE `effects` SET  PlayerEffectID = 35 WHERE ID = 28");    //impact to leatherworking skills
    dbi.Update("UPDATE `effects` SET  PlayerEffectID = 5 WHERE ID = 30");    //reload to slowed
    //dbi.Update("UPDATE `effects` SET  PlayerEffectID = XX WHERE ID = 32");    would change spurs to XX
    //dbi.Update("UPDATE `effects` SET  PlayerEffectID = XX WHERE ID = 34");    would change increased protection to XX
    //dbi.Update("UPDATE `effects` SET  PlayerEffectID = XX WHERE ID = 36");    would change tightly fitted armor to XX
    dbi.Update("UPDATE `effects` SET  Effect_name = 'Skills Raised: Leatherworking' WHERE ID = 28");    //renames leatherwork effect icon
    dbi.Update("UPDATE `effects` SET  Effect_name = 'Restricted Movement' WHERE ID = 30");    //renames slow effect
    dbi.Update("UPDATE `effects` SET  Effect_name = 'Skills Raised: Metalwork and Geology' WHERE ID = 21");    //renames smith apron effect icon
    dbi.Update("UPDATE `effects` SET  Effect_name = 'Skills Raised: Building' WHERE ID = 24");    //renames siege apron effect icon
    dbi.Update("UPDATE `effects` SET  Effect_name = 'Skills Raised: Farming' WHERE ID = 25");    //renames cook apron effect icon
  }
  function RPCLiF::outfitnames() {
    //renaming skill outfit objects to new skill groups
    dbi.Update("UPDATE `objects_types` SET  Name = 'Leatherworking Outfit' WHERE ID = 1580");
    dbi.Update("UPDATE `objects_types` SET  Name = 'Metalworking and Geology Outfit' WHERE ID = 303");
    dbi.Update("UPDATE `objects_types` SET  Name = 'Carpentry Outfit' WHERE ID = 304");
    dbi.Update("UPDATE `objects_types` SET  Name = 'Alchemy Outfit' WHERE ID = 305");
    dbi.Update("UPDATE `objects_types` SET  Name = 'Building Outfit' WHERE ID = 306");
    dbi.Update("UPDATE `objects_types` SET  Name = 'Farming Outfit' WHERE ID = 307");
    //renaming skill outfit recipes to new skill groups
    dbi.Update("UPDATE `recipe` SET  Name = 'Metalworking and Geology Outfit' WHERE ResultObjectTypeID = 303");
    dbi.Update("UPDATE `recipe` SET  Name = 'Carpentry Outfit' WHERE ResultObjectTypeID = 304");
    dbi.Update("UPDATE `recipe` SET  Name = 'Alchemy Outfit' WHERE ResultObjectTypeID = 305");
    dbi.Update("UPDATE `recipe` SET  Name = 'Building Outfit' WHERE ResultObjectTypeID = 306");
    dbi.Update("UPDATE `recipe` SET  Name = 'Farming Outfit' WHERE ResultObjectTypeID = 307");
    //giving skill outfits recipe descriptions
    dbi.Update("UPDATE `recipe` SET  Description = 'Raises Metalworking and Geology Skills' WHERE ResultObjectTypeID = 303");
    dbi.Update("UPDATE `recipe` SET  Description = 'Raises Carpentry Skills' WHERE ResultObjectTypeID = 304");
    dbi.Update("UPDATE `recipe` SET  Description = 'Raises Alchemy Skills' WHERE ResultObjectTypeID = 305");
    dbi.Update("UPDATE `recipe` SET  Description = 'Raises Building Skills' WHERE ResultObjectTypeID = 306");
    dbi.Update("UPDATE `recipe` SET  Description = 'Raises Farming Skills' WHERE ResultObjectTypeID = 307");
  }

