def remove_subfolders(folder: list[str]) -> list[str]:
  folder.sort()
  res = []
  for f in folder:
    if not res or not f.startswith(res[-1] + "/"):
      res.append(f)
  return res
