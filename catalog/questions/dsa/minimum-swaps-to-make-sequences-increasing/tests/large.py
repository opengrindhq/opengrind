"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def large_straight(rng):
  nums1 = [i * 2 for i in range(N)]
  nums2 = [i * 2 + 1 for i in range(N)]
  return {"nums1": nums1, "nums2": nums2}


def two_increasing(rng):
  a = [rng.int(0, 5)]
  b = [rng.int(0, 5)]
  for _ in range(N - 1):
    a.append(a[-1] + rng.int(1, 2))
    b.append(b[-1] + rng.int(1, 2))
  return a, b


def large_scrambled(rng):
  a, b = two_increasing(rng)
  for i in range(N):
    if rng.int(0, 1) == 1:
      a[i], b[i] = b[i], a[i]
  return {"nums1": a, "nums2": b}


def large_blocks(rng):
  a, b = two_increasing(rng)
  i = 0
  flip = False
  while i < N:
    run = rng.int(1, 40)
    if flip:
      for j in range(i, min(N, i + run)):
        a[j], b[j] = b[j], a[j]
    flip = not flip
    i += run
  return {"nums1": a, "nums2": b}
