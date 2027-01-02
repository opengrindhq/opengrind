class Solution {
    public int largestOfThree(int a, int b, int c) {
        int[] numbers = {a, b, c};
        int answer = a;
        for (int i = 0; i < 3; i++) {
            boolean beaten = false;
            for (int j = 0; j < 3; j++) {
                if (j != i && numbers[j] > numbers[i]) {
                    beaten = true;
                    break;
                }
            }
            if (!beaten) answer = numbers[i];
        }
        return answer;
    }
}
