class Solution {
    public List<List<String>> partitionUsers(String[][] events, int n) {
        Set<List<String>> links = new HashSet<>();
        Map<String, Integer> count = new HashMap<>();
        for (String[] e : events) {
            String a = e[1];
            String b = e[2];
            count.putIfAbsent(a, 0);
            count.putIfAbsent(b, 0);
            List<String> key = a.compareTo(b) <= 0 ? List.of(a, b) : List.of(b, a);
            if (e[0].equals("CONNECT")) {
                links.add(key);
            } else {
                links.remove(key);
            }
        }
        for (List<String> link : links) {
            for (String u : link) {
                count.put(u, count.get(u) + 1);
            }
        }
        List<String> fewer = new ArrayList<>();
        List<String> more = new ArrayList<>();
        for (Map.Entry<String, Integer> entry : count.entrySet()) {
            if (entry.getValue() < n) {
                fewer.add(entry.getKey());
            } else {
                more.add(entry.getKey());
            }
        }
        return List.of(fewer, more);
    }
}
