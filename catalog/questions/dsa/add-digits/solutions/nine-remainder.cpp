class Solution {
public:
    int addDigits(int num) {
        if (num == 0) return 0;
        int column = (num - 1) % 9;
        int answer = 1 + column;
        return answer;
    }
};
