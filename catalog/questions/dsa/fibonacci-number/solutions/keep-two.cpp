class Solution {
public:
    int fib(int n) {
        int older = 0, newer = 1;  // the values at positions 0 and 1
        for (int position = 0; position < n; position++) {  // older stands on this position
            int total = older + newer;
            older = newer;
            newer = total;
        }
        return older;
    }
};
