function accountsMerge(accounts) {
  const owner = new Map();
  let groups = [];
  for (const account of accounts) {
    const emails = account.slice(1);
    for (const email of emails) owner.set(email, account[0]);
    // Every group that shares an email with this account is the same person.
    const touched = [];
    const apart = [];
    for (const group of groups) {
      if (emails.some((email) => group.has(email))) touched.push(group);
      else apart.push(group);
    }
    const merged = new Set(emails);
    for (const group of touched) {
      for (const email of group) merged.add(email);
    }
    groups = [...apart, merged];
  }
  return groups.map((group) => {
    const emails = [...group].sort();
    return [owner.get(emails[0]), ...emails];
  });
}
