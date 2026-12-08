#include <vector>
using namespace std;

class Solution {
public:
    vector<int> finalPrices(vector<int>& prices) {
        vector<int> answer(prices);
        vector<int> waiting;
        for (int j = 0; j < (int)prices.size(); j++) {
            while (!waiting.empty() && prices[waiting.back()] >= prices[j]) {
                int i = waiting.back();
                waiting.pop_back();
                answer[i] = prices[i] - prices[j];
            }
            waiting.push_back(j);
        }
        return answer;
    }
};
