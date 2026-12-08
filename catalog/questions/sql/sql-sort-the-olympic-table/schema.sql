CREATE TABLE national_medals (
  nation   TEXT PRIMARY KEY,    -- country name, unique; one row per nation
  golds    INTEGER NOT NULL,    -- gold medals won, never NULL
  silvers  INTEGER NOT NULL,    -- silver medals won, never NULL
  bronzes  INTEGER NOT NULL     -- bronze medals won, never NULL
);
