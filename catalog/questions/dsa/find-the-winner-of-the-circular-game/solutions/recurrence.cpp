class Solution {
public:
    int findTheWinner(int n, int k) {
        // seat is the winner's place, counted from 0 at the round's first friend.
        int seat = 0;
        for (int size = 2; size <= n; size++) {
            // In a circle one friend bigger, the same friend sits k seats further on.
            int moved = seat + k;
            seat = moved % size;
        }
        return seat + 1;
    }
};
