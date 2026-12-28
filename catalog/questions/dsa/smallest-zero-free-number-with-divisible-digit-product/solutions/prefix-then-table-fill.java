class Solution {
    public String smallestNumber(String num, long t) {
        long rest = t;
        int[] need = new int[10];
        for (int p : new int[] {2, 3, 5, 7}) {
            while (rest % p == 0) {
                rest /= p;
                need[p]++;
            }
        }
        if (rest != 1) return "-1";
        int twos = need[2], threes = need[3], fives = need[5], sevens = need[7];

        // Powers of 2 and 3 that each digit supplies. Digits 5 and 7 supply only themselves.
        int[] exp2 = {0, 0, 1, 0, 2, 0, 1, 0, 3, 0};
        int[] exp3 = {0, 0, 0, 1, 0, 0, 1, 0, 0, 2};
        int[] digits23 = {2, 3, 4, 6, 8, 9};
        // best[x][y]: the shortest sorted digit string from 2, 3, 4, 6, 8, 9 that supplies x twos and y threes.
        String[][] best = new String[twos + 1][threes + 1];
        for (int x = 0; x <= twos; x++) {
            for (int y = 0; y <= threes; y++) {
                best[x][y] = "";
                if (x == 0 && y == 0) continue;
                // Try each digit in turn on the best string for what that digit leaves.
                List<String> options = new ArrayList<>();
                for (int d : digits23) {
                    int px = Math.max(0, x - exp2[d]), py = Math.max(0, y - exp3[d]);
                    if (px == x && py == y) continue;
                    char[] cs = (best[px][py] + (char) ('0' + d)).toCharArray();
                    Arrays.sort(cs);
                    options.add(new String(cs));
                }
                String choice = options.get(0);
                for (String s : options) {
                    if (s.length() < choice.length() || (s.length() == choice.length() && s.compareTo(choice) < 0)) {
                        choice = s;
                    }
                }
                best[x][y] = choice;
            }
        }

        int length = num.length();
        int[] got2 = new int[length + 1], got3 = new int[length + 1];
        int[] got5 = new int[length + 1], got7 = new int[length + 1];
        boolean[] zeroFree = new boolean[length + 1];
        zeroFree[0] = true;
        for (int i = 0; i < length; i++) {
            int g = num.charAt(i) - '0';
            got2[i + 1] = got2[i] + exp2[g];
            got3[i + 1] = got3[i] + exp3[g];
            got5[i + 1] = got5[i] + (g == 5 ? 1 : 0);
            got7[i + 1] = got7[i] + (g == 7 ? 1 : 0);
            zeroFree[i + 1] = zeroFree[i] && g != 0;
        }

        if (zeroFree[length] && got2[length] >= twos && got3[length] >= threes && got5[length] >= fives && got7[length] >= sevens) {
            return num;
        }
        for (int i = length - 1; i >= 0; i--) {
            if (!zeroFree[i]) continue;
            int room = length - i - 1;
            for (int d = num.charAt(i) - '0' + 1; d <= 9; d++) {
                int left2 = Math.max(0, twos - got2[i] - exp2[d]);
                int left3 = Math.max(0, threes - got3[i] - exp3[d]);
                int left5 = Math.max(0, fives - got5[i] - (d == 5 ? 1 : 0));
                int left7 = Math.max(0, sevens - got7[i] - (d == 7 ? 1 : 0));
                String base = best[left2][left3];
                int needed = base.length() + left5 + left7;
                if (needed <= room) {
                    return num.substring(0, i) + (char) ('0' + d) + fill(room, base, left5, left7);
                }
            }
        }
        String base = best[twos][threes];
        int size = Math.max(length + 1, base.length() + fives + sevens);
        return fill(size, base, fives, sevens);
    }

    private static String fill(int m, String base, int f5, int f7) {
        StringBuilder digits = new StringBuilder(base);
        for (int i = 0; i < f5; i++) digits.append('5');
        for (int i = 0; i < f7; i++) digits.append('7');
        char[] cs = digits.toString().toCharArray();
        Arrays.sort(cs);
        StringBuilder out = new StringBuilder();
        for (int i = cs.length; i < m; i++) out.append('1');
        return out.append(cs).toString();
    }
}
