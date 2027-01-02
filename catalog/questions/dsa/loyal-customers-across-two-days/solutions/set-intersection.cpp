#include <unordered_map>
#include <unordered_set>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> loyalCustomers(vector<int>& firstCustomers, vector<int>& firstPages, vector<int>& secondCustomers, vector<int>& secondPages) {
        unordered_map<int, unordered_set<int>> first, second;
        for (size_t i = 0; i < firstCustomers.size(); i++) first[firstCustomers[i]].insert(firstPages[i]);
        for (size_t i = 0; i < secondCustomers.size(); i++) second[secondCustomers[i]].insert(secondPages[i]);
        vector<int> result;
        for (auto& [customer, pages] : first) {
            auto other = second.find(customer);
            if (other == second.end()) continue;
            // A page viewed on both days is in the joined set once.
            unordered_set<int> together = pages;
            together.insert(other->second.begin(), other->second.end());
            if (together.size() >= 2) result.push_back(customer);
        }
        return result;
    }
};
