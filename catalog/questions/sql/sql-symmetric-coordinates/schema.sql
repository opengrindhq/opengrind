CREATE TABLE plot_stakes (
  stake_id INTEGER PRIMARY KEY,
  grid_x   INTEGER NOT NULL,   -- column position of the spot
  grid_y   INTEGER NOT NULL    -- row position of the spot; several stakes can share a spot
);
