#include <vector>
using namespace std;

class Solution {
public:
    vector<int> finalPrices(vector<int>& prices) {
        vector<int> answer(prices);
        vector<int> waiting;
        for (int j = 0; j < (int)prices.size(); j++) {
            int price = prices[j];
            while (!waiting.empty() && prices[waiting.back()] >= price) {
                int i = waiting.back();
                waiting.pop_back();
                int pay = prices[i] - price;
                answer[i] = pay;
            }
            waiting.push_back(j);
        }
        return answer;
    }
};
