CREATE TABLE choir_members (
  member_id  INTEGER PRIMARY KEY,
  full_name  TEXT NOT NULL
);

CREATE TABLE stipends (
  member_id  INTEGER PRIMARY KEY,  -- the member this stipend belongs to
  amount_gbp INTEGER               -- pounds for the season; NULL means not set yet
);
