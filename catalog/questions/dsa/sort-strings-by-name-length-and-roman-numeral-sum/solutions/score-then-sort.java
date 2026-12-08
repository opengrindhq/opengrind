class Solution {
    public String[] sortEntries(String[] entries) {
        String[] out = entries.clone();
        Arrays.sort(out, Comparator.comparingInt(Solution::scoreOf));
        return out;
    }

    private static int letterValue(char c) {
        switch (c) {
            case 'I': return 1;
            case 'V': return 5;
            case 'X': return 10;
            case 'L': return 50;
            case 'C': return 100;
            case 'D': return 500;
            case 'M': return 1000;
            default: return 0;
        }
    }

    private static int scoreOf(String entry) {
        int space = entry.indexOf(' ');
        String numeral = entry.substring(space + 1);
        int total = 0;
        for (int i = 0; i < numeral.length(); i++) {
            int v = letterValue(numeral.charAt(i));
            if (i + 1 < numeral.length() && v < letterValue(numeral.charAt(i + 1))) total -= v;
            else total += v;
        }
        return space + total;
    }
}
