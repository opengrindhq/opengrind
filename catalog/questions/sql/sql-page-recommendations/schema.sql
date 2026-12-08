CREATE TABLE singer_links (
  link_id       INTEGER PRIMARY KEY,
  first_singer  INTEGER NOT NULL,  -- one of the two singers in the friendship
  second_singer INTEGER NOT NULL   -- the other singer; the pair may be stored in either order
);

CREATE TABLE page_fans (
  singer_id INTEGER NOT NULL,      -- the singer who likes the page
  page_id   INTEGER NOT NULL,      -- the page they like
  PRIMARY KEY (singer_id, page_id)
);
