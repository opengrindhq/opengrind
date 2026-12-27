class Solution {
    public int maxDiff(int num) {
        String s = String.valueOf(num);
        int high = num, low = num;
        for (char x : s.toCharArray()) {
            // Keeping x as it is gives num, so these start there.
            int smallest = num, largest = num;
            for (char y = '0'; y <= '9'; y++) {
                String result = s.replace(x, y);
                // A result that starts with 0 is not allowed.
                if (result.charAt(0) == '0') continue;
                int value = Integer.parseInt(result);
                smallest = Math.min(smallest, value);
                largest = Math.max(largest, value);
            }
            low = Math.min(low, smallest);
            high = Math.max(high, largest);
        }
        return high - low;
    }
}
