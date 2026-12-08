class Solution {
    public String kthDistinct(String[] arr, int k) {
        HashMap<String, Integer> counts = new HashMap<>();
        for (String word : arr) {
            counts.put(word, counts.getOrDefault(word, 0) + 1);
        }
        int found = 0;
        for (String word : arr) {
            if (counts.get(word) == 1) {
                found++;
                if (found == k) {
                    return word;
                }
            }
        }
        return "";
    }
}
