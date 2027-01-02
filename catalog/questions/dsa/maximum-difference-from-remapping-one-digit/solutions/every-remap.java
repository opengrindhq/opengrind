class Solution {
    public int minMaxDifference(int num) {
        String digits = Integer.toString(num);
        int largest = num, smallest = num;
        for (char old : digits.toCharArray()) {
            for (char next = '0'; next <= '9'; next++) {
                String result = digits.replace(old, next);  // every copy of old changes
                largest = Math.max(largest, Integer.parseInt(result));
                smallest = Math.min(smallest, Integer.parseInt(result));
            }
        }
        return largest - smallest;
    }
}
