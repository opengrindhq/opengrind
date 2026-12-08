class Solution {
    private int best;

    public int maxLength(String[] arr) {
        List<int[]> words = new ArrayList<>();
        for (String w : arr) {
            int bits = 0;
            boolean ok = true;
            for (char ch : w.toCharArray()) {
                int bit = 1 << (ch - 'a');
                if ((bits & bit) != 0) {
                    ok = false;
                    break;
                }
                bits |= bit;
            }
            if (ok) words.add(new int[] {bits, w.length()});
        }
        best = 0;
        search(words, 0, 0, 0);
        return best;
    }

    private void search(List<int[]> words, int start, int used, int total) {
        best = Math.max(best, total);
        for (int j = start; j < words.size(); j++) {
            int[] word = words.get(j);
            if ((used & word[0]) == 0) {
                search(words, j + 1, used | word[0], total + word[1]);
            }
        }
    }
}
