#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> processQueries(vector<int>& queries, int m) {
        vector<int> order;
        for (int v = 1; v <= m; v++) order.push_back(v);
        vector<int> answers;
        for (int v : queries) {
            int i = (int)(find(order.begin(), order.end(), v) - order.begin());
            answers.push_back(i);
            order.erase(order.begin() + i);
            order.insert(order.begin(), v);
        }
        return answers;
    }
};
