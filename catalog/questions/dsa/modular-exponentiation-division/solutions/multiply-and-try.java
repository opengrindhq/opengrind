class Solution {
    public int powerThenDivide(int a, int b, int c, int m) {
        if (m == 1) return 0;
        long power = 1;
        for (int used = 0; used < b; used++) {
            long product = power * a;
            power = product % m;
        }
        // Look for the number that turns C into 1, counting only what is left over after whole Ms.
        long inverse = 0, leftOver = 0;
        while (leftOver != 1) {
            inverse++;
            long multiple = c * inverse;
            leftOver = multiple % m;
        }
        long undone = power * inverse;
        long answer = undone % m;
        return (int) answer;
    }
}
