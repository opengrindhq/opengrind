class Solution {
    public String frequencySort(String s) {
        StringBuilder out = new StringBuilder();
        String left = s;
        while (!left.isEmpty()) {
            // Recount what is left, then write every copy of the most frequent character.
            Map<Character, Integer> counts = new HashMap<>();
            for (char ch : left.toCharArray()) {
                counts.merge(ch, 1, Integer::sum);
            }
            char best = left.charAt(0);
            for (char ch : counts.keySet()) {
                if (counts.get(ch) > counts.get(best)) {
                    best = ch;
                }
            }
            out.append(String.valueOf(best).repeat(counts.get(best)));
            StringBuilder rest = new StringBuilder();
            for (char ch : left.toCharArray()) {
                if (ch != best) {
                    rest.append(ch);
                }
            }
            left = rest.toString();
        }
        return out.toString();
    }
}
