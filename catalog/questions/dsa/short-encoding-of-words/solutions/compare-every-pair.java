class Solution {
    public int minimumLengthEncoding(String[] words) {
        List<String> unique = new ArrayList<>(new LinkedHashSet<>(Arrays.asList(words))); // each word once, in the order given
        int total = 0;
        for (int i = 0; i < unique.size(); i++) {
            String word = unique.get(i);
            boolean inside = false;
            for (int j = 0; j < unique.size(); j++) {
                String other = unique.get(j);
                if (i != j && other.endsWith(word)) {
                    inside = true;
                    break;
                }
            }
            if (!inside) {
                int cost = word.length() + 1;
                total += cost;
            }
        }
        return total;
    }
}
