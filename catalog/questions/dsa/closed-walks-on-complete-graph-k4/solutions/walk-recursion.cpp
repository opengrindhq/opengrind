class Solution {
public:
    int countClosedWalks(int n) {
        return (int)(walks(0, n) % 1000000007LL);
    }

private:
    long long walks(int vertex, int stepsLeft) {
        if (stepsLeft == 0) return vertex == 0 ? 1 : 0;
        long long total = 0;
        for (int nxt = 0; nxt < 4; nxt++) {
            if (nxt != vertex) total += walks(nxt, stepsLeft - 1);
        }
        return total;
    }
};
