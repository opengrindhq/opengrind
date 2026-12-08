class Solution {
    public List<String> countWords(String s) {
        Map<String, Integer> counts = new HashMap<>();
        StringTokenizer tokens = new StringTokenizer(s);
        while (tokens.hasMoreTokens()) {
            counts.merge(tokens.nextToken(), 1, Integer::sum);
        }
        List<String> out = new ArrayList<>();
        for (Map.Entry<String, Integer> e : counts.entrySet()) {
            out.add(e.getKey() + " " + e.getValue());
        }
        return out;
    }
}
