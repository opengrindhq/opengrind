class Solution {
    public int missingDigit(String equation) {
        String spaced = equation.replace('/', ' ').replace('=', ' ').trim();
        String[] parts = spaced.split("\\s+");
        for (int digit = 0; digit <= 9; digit++) {
            String filled = parts[1].replace('x', (char) ('0' + digit));
            if (filled.charAt(0) == '0') continue;
            if (Integer.parseInt(parts[0]) == Integer.parseInt(filled) * Integer.parseInt(parts[2])) {
                return digit;
            }
        }
        return -1;
    }
}
