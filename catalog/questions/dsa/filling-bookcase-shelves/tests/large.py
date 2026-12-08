"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 1000


def large_equal_books(rng):
  books = [[2, 5] for _ in range(N)]
  return {"books": books, "shelf_width": 10}


def large_varying_widths(rng):
  books = []
  for _ in range(N):
    w = rng.int(1, 10)
    h = rng.int(1, 50)
    books.append([w, h])
  return {"books": books, "shelf_width": 20}


def large_random(rng):
  books = []
  for _ in range(N):
    w = rng.int(1, 50)
    h = rng.int(1, 500)
    books.append([w, h])
  return {"books": books, "shelf_width": 100}
