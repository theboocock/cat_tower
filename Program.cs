using CatTower;

var game = new CatTowerGame(seed: 42);
game.SetupDefaultScenario();
game.Run(maxTicks: 120);
