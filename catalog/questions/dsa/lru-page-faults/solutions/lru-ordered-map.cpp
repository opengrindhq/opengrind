#include <iterator>
#include <list>
#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    int lruPageFaults(vector<int>& pages, int capacity) {
        list<int> order;
        unordered_map<int, list<int>::iterator> where;
        int faults = 0;
        for (int page : pages) {
            auto found = where.find(page);
            if (found != where.end()) {
                order.erase(found->second);
            } else {
                faults++;
                if ((int)order.size() == capacity) {
                    where.erase(order.front());
                    order.pop_front();
                }
            }
            order.push_back(page);
            where[page] = prev(order.end());
        }
        return faults;
    }
};
