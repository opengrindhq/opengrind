class Solution {
    // The gaps joined with commas, such as "1,1,": equal texts mean equal lists.
    private String gapList(String word) {
        int[] places = new int[word.length()];
        for (int i = 0; i < places.length; i++) places[i] = word.charAt(i) - 'a';
        StringBuilder key = new StringBuilder();
        for (int i = 0; i + 1 < places.length; i++) {
            key.append(places[i + 1] - places[i]).append(',');
        }
        return key.toString();
    }

    public String oddString(String[] words) {
        int n = words.length;
        String[] lists = new String[n];
        Map<String, Integer> counts = new HashMap<>();
        for (int i = 0; i < n; i++) {
            String gaps = gapList(words[i]);
            lists[i] = gaps;
            counts.merge(gaps, 1, Integer::sum);
        }
        for (int i = 0; i < n; i++) {
            int count = counts.get(lists[i]);
            if (count == 1) return words[i];
        }
        return "";
    }
}
