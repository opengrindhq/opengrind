class Solution {
    public List<String> fullJustify(String[] words, int maxWidth) {
        List<String> lines = new ArrayList<>();
        int n = words.length;
        int i = 0;
        while (i < n) {
            // Take words while the next one, and the space before it, still fit.
            int end = i + 1;
            int length = words[i].length();
            while (end < n) {
                int need = length + 1 + words[end].length();
                if (need > maxWidth) {
                    break;
                }
                length = need;
                end++;
            }
            int gaps = end - i - 1;
            StringBuilder line = new StringBuilder(words[i]);
            if (end == n || gaps == 0) {
                for (int k = i + 1; k < end; k++) {
                    line.append(' ').append(words[k]);
                }
                while (line.length() < maxWidth) {
                    line.append(' ');
                }
            } else {
                int letters = 0;
                for (int k = i; k < end; k++) {
                    letters += words[k].length();
                }
                int spare = maxWidth - letters;
                int each = spare / gaps;
                int extra = spare % gaps;
                for (int k = 0; k < gaps; k++) {
                    // The first `extra` gaps, counting from the left, take one more space.
                    int bonus = k < extra ? 1 : 0;
                    int spaces = each + bonus;
                    for (int s = 0; s < spaces; s++) {
                        line.append(' ');
                    }
                    line.append(words[i + k + 1]);
                }
            }
            lines.add(line.toString());
            i = end;
        }
        return lines;
    }
}
