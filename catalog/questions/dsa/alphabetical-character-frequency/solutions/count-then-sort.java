class Solution {
    public List<String> charCounts(String s) {
        TreeMap<Character, Integer> counts = new TreeMap<>();
        for (char c : s.toCharArray()) {
            if (c != ' ') counts.merge(c, 1, Integer::sum);
        }
        List<String> out = new ArrayList<>();
        for (Map.Entry<Character, Integer> e : counts.entrySet()) {
            out.add(e.getKey() + " " + e.getValue());
        }
        return out;
    }
}
