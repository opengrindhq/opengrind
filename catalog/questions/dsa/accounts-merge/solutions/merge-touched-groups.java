class Solution {
    public List<List<String>> accountsMerge(List<List<String>> accounts) {
        Map<String, String> owner = new HashMap<>();
        List<Set<String>> groups = new ArrayList<>();
        for (List<String> account : accounts) {
            List<String> emails = account.subList(1, account.size());
            for (String email : emails) owner.put(email, account.get(0));
            // Every group that shares an email with this account is the same person.
            List<Set<String>> touched = new ArrayList<>();
            List<Set<String>> apart = new ArrayList<>();
            for (Set<String> group : groups) {
                boolean shares = false;
                for (String email : emails) shares = shares || group.contains(email);
                if (shares) touched.add(group);
                else apart.add(group);
            }
            Set<String> merged = new HashSet<>(emails);
            for (Set<String> group : touched) merged.addAll(group);
            groups = apart;
            groups.add(merged);
        }
        List<List<String>> result = new ArrayList<>();
        for (Set<String> group : groups) {
            List<String> emails = new ArrayList<>(group);
            Collections.sort(emails);
            List<String> person = new ArrayList<>();
            person.add(owner.get(emails.get(0)));
            person.addAll(emails);
            result.add(person);
        }
        return result;
    }
}
