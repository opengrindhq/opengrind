class Solution {
    public List<String> findAllConcatenatedWordsInADict(String[] words) {
        String[] byLength = words.clone();
        Arrays.sort(byLength, (a, b) -> a.length() - b.length());
        Set<String> shorter = new HashSet<>();
        List<String> result = new ArrayList<>();
        for (String w : byLength) {
            boolean[] reach = new boolean[w.length() + 1];  // reach[i]: the first i letters split into words already in the set
            reach[0] = true;
            for (int end = 1; end <= w.length(); end++) {
                boolean found = false;
                for (int start = 0; start < end; start++) {
                    String piece = w.substring(start, end);
                    if (reach[start] && shorter.contains(piece)) {
                        found = true;
                        break;
                    }
                }
                reach[end] = found;
            }
            if (reach[w.length()]) result.add(w);
            shorter.add(w);  // only now, so w is never its own piece
        }
        return result;
    }
}
