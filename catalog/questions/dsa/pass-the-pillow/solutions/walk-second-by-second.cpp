class Solution {
public:
    int passThePillow(int n, int time) {
        int holder = 1, direction = 1;
        for (int second = 0; second < time; second++) {
            if (holder == n) {
                direction = -1;
            } else if (holder == 1) {
                direction = 1;
            }
            holder += direction;
        }
        return holder;
    }
};
