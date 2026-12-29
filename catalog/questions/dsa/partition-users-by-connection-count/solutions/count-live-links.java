class Solution {
    public List<List<String>> partitionUsers(String[][] events, int n) {
        Set<List<String>> links = new HashSet<>(); // the pairs linked right now
        Map<String, Integer> count = new HashMap<>();
        for (String[] e : events) {
            String a = e[1];
            String b = e[2];
            count.putIfAbsent(a, 0); // every user named gets a place, linked or not
            count.putIfAbsent(b, 0);
            // One name for the pair, whichever user comes first.
            List<String> key = a.compareTo(b) <= 0 ? List.of(a, b) : List.of(b, a);
            if (e[0].equals("CONNECT")) {
                links.add(key);
            } else {
                links.remove(key);
            }
        }
        for (List<String> link : links) {
            String first = link.get(0);
            String second = link.get(1);
            count.put(first, count.get(first) + 1);
            count.put(second, count.get(second) + 1);
        }
        List<String> fewer = new ArrayList<>();
        List<String> more = new ArrayList<>();
        for (Map.Entry<String, Integer> entry : count.entrySet()) {
            String user = entry.getKey();
            int total = entry.getValue();
            if (total < n) {
                fewer.add(user);
            } else {
                more.add(user);
            }
        }
        return List.of(fewer, more);
    }
}
