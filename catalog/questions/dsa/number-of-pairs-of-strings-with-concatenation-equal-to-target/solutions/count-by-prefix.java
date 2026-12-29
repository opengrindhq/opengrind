class Solution {
    public int numOfPairs(String[] nums, String target) {
        Map<String, Integer> counts = new HashMap<>();
        for (String text : nums) counts.merge(text, 1, Integer::sum);
        int total = 0;
        for (String word : nums) {
            if (target.length() > word.length() && target.startsWith(word)) {
                String rest = target.substring(word.length());
                int copies = counts.getOrDefault(rest, 0);
                int partners = copies;
                if (rest.equals(word)) partners--;  // a position cannot pair with itself
                total += partners;
            }
        }
        return total;
    }
}
