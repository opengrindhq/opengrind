class Solution {
    public int countSentenceFits(String[] sentence, int rows, int cols) {
        int n = sentence.length;
        int copies = 0;
        int word = 0;
        for (int line = 0; line < rows; line++) {
            int room = cols;
            boolean first = true;
            while (true) {
                String typed = sentence[word];
                // Every word on a line but the first needs a space before it.
                int space = first ? 0 : 1;
                int need = space + typed.length();
                if (need > room) break;
                room -= need;
                first = false;
                if (word == n - 1) copies++;
                word = (word + 1) % n;
            }
        }
        return copies;
    }
}
