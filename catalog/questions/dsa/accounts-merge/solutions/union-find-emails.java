class Solution {
    public List<List<String>> accountsMerge(List<List<String>> accounts) {
        Map<String, String> parent = new HashMap<>();
        Map<String, String> owner = new HashMap<>();
        for (List<String> account : accounts) {
            for (int j = 1; j < account.size(); j++) {
                String email = account.get(j);
                owner.put(email, account.get(0));
                parent.putIfAbsent(email, email);
                String first = find(parent, account.get(1));
                String other = find(parent, email);
                if (!first.equals(other)) parent.put(other, first);
            }
        }
        Map<String, List<String>> groups = new HashMap<>();
        for (String member : parent.keySet()) {
            groups.computeIfAbsent(find(parent, member), k -> new ArrayList<>()).add(member);
        }
        List<List<String>> result = new ArrayList<>();
        for (Map.Entry<String, List<String>> group : groups.entrySet()) {
            List<String> emails = group.getValue();
            Collections.sort(emails);
            List<String> merged = new ArrayList<>();
            merged.add(owner.get(group.getKey()));
            merged.addAll(emails);
            result.add(merged);
        }
        return result;
    }

    private static String find(Map<String, String> parent, String email) {
        while (!parent.get(email).equals(email)) {
            parent.put(email, parent.get(parent.get(email)));
            email = parent.get(email);
        }
        return email;
    }
}
