class Solution {
    public List<String> charCounts(String s) {
        Map<Character, Integer> counts = new HashMap<>();
        for (char c : s.toCharArray()) {
            if (c != ' ') counts.merge(c, 1, Integer::sum);
        }
        List<Character> order = new ArrayList<>(counts.keySet());
        Collections.sort(order); // each different character once, lowest code first
        List<String> out = new ArrayList<>();
        for (char key : order) {
            out.add(key + " " + counts.get(key));
        }
        return out;
    }
}
