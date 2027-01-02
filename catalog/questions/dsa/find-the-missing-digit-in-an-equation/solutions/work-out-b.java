class Solution {
    public int missingDigit(String equation) {
        String[] parts = equation.replace('/', ' ').replace('=', ' ').trim().split("\\s+");
        String bText = parts[1];
        int b = Integer.parseInt(parts[0]) / Integer.parseInt(parts[2]);
        String bDigits = String.valueOf(b);
        for (int place = 0; place < bText.length(); place++) {
            if (bText.charAt(place) == 'x') return bDigits.charAt(place) - '0';
        }
        return -1;
    }
}
