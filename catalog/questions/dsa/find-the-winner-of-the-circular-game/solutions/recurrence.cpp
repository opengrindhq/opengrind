class Solution {
public:
    int findTheWinner(int n, int k) {
        int seat = 0;
        for (int size = 2; size <= n; size++) {
            seat = (seat + k) % size;
        }
        return seat + 1;
    }
};
