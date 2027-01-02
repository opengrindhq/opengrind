class Solution {
    public int missingDigit(String equation) {
        String[] parts = equation.replace('/', ' ').replace('=', ' ').trim().split("\\s+");
        int a = Integer.parseInt(parts[0]);
        String bText = parts[1];
        int c = Integer.parseInt(parts[2]);
        for (int digit = 0; digit <= 9; digit++) {
            String filled = bText.replace('x', (char) ('0' + digit));
            if (filled.charAt(0) == '0') continue;
            int product = Integer.parseInt(filled) * c;
            if (product == a) return digit;
        }
        return -1;
    }
}
