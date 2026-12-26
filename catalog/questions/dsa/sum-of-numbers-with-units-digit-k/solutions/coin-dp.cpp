class Solution {
public:
    int minimumNumbers(int num, int k) {
        // Every positive number that ends in k is a coin, and we want the fewest coins that make num.
        vector<int> coins;
        for (int v = 1; v <= num; v++) {
            if (v % 10 == k) {
                coins.push_back(v);
            }
        }
        const int INF = num + 1;  // more coins than any total could take
        vector<int> fewest(num + 1, INF);
        fewest[0] = 0;
        for (int total = 1; total <= num; total++) {
            for (int coin : coins) {
                if (coin <= total && fewest[total - coin] + 1 < fewest[total]) {
                    fewest[total] = fewest[total - coin] + 1;
                }
            }
        }
        return fewest[num] == INF ? -1 : fewest[num];
    }
};
