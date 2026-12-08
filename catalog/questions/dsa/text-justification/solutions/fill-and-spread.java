class Solution {
    public List<String> fullJustify(String[] words, int maxWidth) {
        List<String> lines = new ArrayList<>();
        int n = words.length;
        int i = 0;
        while (i < n) {
            int end = i + 1;
            int length = words[i].length();
            while (end < n && length + 1 + words[end].length() <= maxWidth) {
                length += 1 + words[end].length();
                end++;
            }
            StringBuilder line = new StringBuilder();
            if (end == n || end - i == 1) {
                for (int k = i; k < end; k++) {
                    if (k > i) {
                        line.append(' ');
                    }
                    line.append(words[k]);
                }
                while (line.length() < maxWidth) {
                    line.append(' ');
                }
            } else {
                int gaps = end - i - 1;
                int letters = 0;
                for (int k = i; k < end; k++) {
                    letters += words[k].length();
                }
                int spare = maxWidth - letters;
                int each = spare / gaps;
                int extra = spare % gaps;
                for (int k = i; k < end - 1; k++) {
                    line.append(words[k]);
                    int spaces = each + (k - i < extra ? 1 : 0);
                    for (int s = 0; s < spaces; s++) {
                        line.append(' ');
                    }
                }
                line.append(words[end - 1]);
            }
            lines.add(line.toString());
            i = end;
        }
        return lines;
    }
}
