#include <unordered_set>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> loyalCustomers(vector<int>& firstCustomers, vector<int>& firstPages, vector<int>& secondCustomers, vector<int>& secondPages) {
        vector<int> result;
        unordered_set<int> customers(firstCustomers.begin(), firstCustomers.end());
        for (int customer : customers) {
            unordered_set<int> pages;
            bool onDayTwo = false;
            for (size_t i = 0; i < firstCustomers.size(); i++) {
                if (firstCustomers[i] == customer) pages.insert(firstPages[i]);
            }
            for (size_t i = 0; i < secondCustomers.size(); i++) {
                if (secondCustomers[i] == customer) {
                    pages.insert(secondPages[i]);
                    onDayTwo = true;
                }
            }
            if (onDayTwo && pages.size() >= 2) result.push_back(customer);
        }
        return result;
    }
};
