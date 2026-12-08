"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 40_000


def large_all_subfolders(rng):
  folders = ["/root"]
  for i in range(1, N):
    folders.append(f"/root/sub{i}")
  return {"folder": folders}


def large_many_roots(rng):
  folders = []
  for i in range(N // 2):
    folders.append(f"/folder{i}")
    folders.append(f"/folder{i}/sub")
  return {"folder": folders}


def large_random(rng):
  folders = []
  for i in range(N):
    k = rng.int(1, 3)
    parts = [f"d{rng.int(1, 100)}" for _ in range(k)]
    folders.append("/" + "/".join(parts) + f"/f{i}")
  return {"folder": folders}
