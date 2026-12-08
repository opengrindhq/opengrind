CREATE TABLE press_titles (
  title_id  INTEGER PRIMARY KEY,
  title     TEXT NOT NULL UNIQUE,
  first_on  TEXT NOT NULL      -- date the title first went on sale, 'YYYY-MM-DD'
);

CREATE TABLE copy_sales (
  sale_id   INTEGER PRIMARY KEY,
  title_id  INTEGER NOT NULL,  -- the title that was sold; always a title_id of press_titles
  sold_on   TEXT NOT NULL,     -- day of the sale, 'YYYY-MM-DD'; many sales can share a day
  copies    INTEGER NOT NULL   -- copies covered by this sale record
);
