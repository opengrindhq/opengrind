class Solution {
public:
    int minimumOneBitOperations(int n) {
        int answer = 0;
        for (; n > 0; n >>= 1) answer ^= n;
        return answer;
    }
};
