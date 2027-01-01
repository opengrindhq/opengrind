class Solution {
    // The gaps joined with commas, such as "1,1,": equal texts mean equal lists.
    private String gapList(String word) {
        int[] places = new int[word.length()];
        for (int i = 0; i < places.length; i++) places[i] = word.charAt(i) - 'a';
        StringBuilder gaps = new StringBuilder();
        for (int i = 0; i + 1 < places.length; i++) {
            gaps.append(places[i + 1] - places[i]).append(',');
        }
        return gaps.toString();
    }

    public String oddString(String[] words) {
        int n = words.length;
        String[] lists = new String[n];
        for (int i = 0; i < n; i++) lists[i] = gapList(words[i]);
        for (int i = 0; i < n; i++) {
            List<Integer> twins = new ArrayList<>();  // the other words with the same gap list as words[i]
            for (int j = 0; j < n; j++) {
                if (j != i && lists[j].equals(lists[i])) twins.add(j);
            }
            if (twins.isEmpty()) return words[i];
        }
        return "";
    }
}
