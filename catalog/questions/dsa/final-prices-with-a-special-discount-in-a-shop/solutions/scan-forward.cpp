#include <vector>
using namespace std;

class Solution {
public:
    vector<int> finalPrices(vector<int>& prices) {
        vector<int> answer;
        int n = prices.size();
        for (int i = 0; i < n; i++) {
            int p = prices[i];
            int discount = 0;
            for (int j = i + 1; j < n; j++) {
                if (prices[j] <= p) {
                    discount = prices[j];
                    break;
                }
            }
            int pay = p - discount;
            answer.push_back(pay);
        }
        return answer;
    }
};
