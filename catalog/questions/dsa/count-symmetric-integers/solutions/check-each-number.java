class Solution {
    public int countSymmetricIntegers(int low, int high) {
        int count = 0;
        for (int num = low; num <= high; num++) {
            String s = Integer.toString(num);
            int len = s.length();
            if (len % 2 == 0) {
                int half = len / 2;
                int firstSum = 0;
                int secondSum = 0;
                for (int i = 0; i < half; i++) {
                    firstSum += s.charAt(i) - '0';
                    secondSum += s.charAt(i + half) - '0';
                }
                if (firstSum == secondSum) {
                    count++;
                }
            }
        }
        return count;
    }
}
