#include <set>
#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> loyalCustomers(vector<int>& firstCustomers, vector<int>& firstPages, vector<int>& secondCustomers, vector<int>& secondPages) {
        unordered_map<int, set<int>> first, second;
        for (size_t i = 0; i < firstCustomers.size(); i++) first[firstCustomers[i]].insert(firstPages[i]);
        for (size_t i = 0; i < secondCustomers.size(); i++) second[secondCustomers[i]].insert(secondPages[i]);
        vector<int> result;
        for (auto& [customer, pages] : first) {
            auto it = second.find(customer);
            if (it == second.end()) continue;
            set<int> all = pages;
            all.insert(it->second.begin(), it->second.end());
            if (all.size() >= 2) result.push_back(customer);
        }
        return result;
    }
};
