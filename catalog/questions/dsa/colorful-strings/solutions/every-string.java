class Solution {
    public long countStrings(int n, int r, int b, int g) {
        String letters = "RBG";
        long endings = 1; // ways to fill the places after the first
        for (int i = 1; i < n; i++) {
            endings *= 3;
        }
        long total = 0;
        for (int first = 0; first < 3; first++) {
            long kept = 0; // strings with this first letter that have enough of every letter
            for (long code = 0; code < endings; code++) {
                StringBuilder s = new StringBuilder();
                s.append(letters.charAt(first));
                long rest = code; // each base-3 digit picks one letter
                for (int i = 1; i < n; i++) {
                    s.append(letters.charAt((int) (rest % 3)));
                    rest /= 3;
                }
                int red = 0, blue = 0, green = 0;
                for (int i = 0; i < s.length(); i++) {
                    char letter = s.charAt(i);
                    if (letter == 'R') red++;
                    else if (letter == 'B') blue++;
                    else green++;
                }
                if (red >= r && blue >= b && green >= g) {
                    kept++;
                }
            }
            total += kept;
        }
        return total;
    }
}
