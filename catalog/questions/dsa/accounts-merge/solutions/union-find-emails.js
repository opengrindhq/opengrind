function accountsMerge(accounts) {
  const parent = new Map();
  const owner = new Map();
  const find = (email) => {
    while (parent.get(email) !== email) {
      parent.set(email, parent.get(parent.get(email)));
      email = parent.get(email);
    }
    return email;
  };
  for (const account of accounts) {
    for (let j = 1; j < account.length; j++) {
      const email = account[j];
      owner.set(email, account[0]);
      if (!parent.has(email)) parent.set(email, email);
      const first = find(account[1]);
      const other = find(email);
      if (first !== other) parent.set(other, first);
    }
  }
  const groups = new Map();
  for (const email of parent.keys()) {
    const root = find(email);
    if (!groups.has(root)) groups.set(root, []);
    groups.get(root).push(email);
  }
  const result = [];
  for (const [root, emails] of groups) {
    result.push([owner.get(root), ...emails.sort()]);
  }
  return result;
}
