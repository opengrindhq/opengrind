class Solution {
    public int numOfPairs(String[] nums, String target) {
        Map<String, Integer> counts = new HashMap<>();
        for (String word : nums) counts.merge(word, 1, Integer::sum);
        int total = 0;
        for (String word : nums) {
            if (target.length() > word.length() && target.startsWith(word)) {
                String rest = target.substring(word.length());
                total += counts.getOrDefault(rest, 0);
                if (rest.equals(word)) total--;
            }
        }
        return total;
    }
}
