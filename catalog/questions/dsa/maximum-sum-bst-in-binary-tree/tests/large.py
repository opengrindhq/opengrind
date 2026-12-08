"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Trees are written in level order, with null for a missing child.
Expected outputs are computed by the build, never written here."""


def large_balanced_bst(rng):
  k = 40000
  inorder = []

  def get_inorder(idx):
    if idx >= k:
      return
    get_inorder(2 * idx + 1)
    inorder.append(idx)
    get_inorder(2 * idx + 2)

  get_inorder(0)
  val_at_idx = [0] * k
  for val, idx in enumerate(inorder, 1):
    val_at_idx[idx] = val
  return {"root": val_at_idx}


def large_skewed_invalid(rng):
  out = []
  for i in range(40000):
    val = 40000 - i if i % 10 == 0 else i
    out += [val, None]
  out.pop()
  return {"root": out}


def large_left_chain(rng):
  out = [20000]
  for i in range(1, 40000):
    out += [20000 - i, None]
  return {"root": out}


def large_random_tree(rng):
  count = 40000
  out = [rng.int(1, 100)]
  queue = [0]
  head = 0
  made = 1
  while head < len(queue) and made < count:
    curr = queue[head]
    head += 1
    for _ in range(2):
      if made < count and rng.int(1, 100) <= 75:
        out.append(rng.int(-100, 100))
        queue.append(len(out) - 1)
        made += 1
      else:
        out.append(None)
  while out and out[-1] is None:
    out.pop()
  return {"root": out}
