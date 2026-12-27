#include <iterator>
#include <list>
#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    int lruPageFaults(vector<int>& pages, int capacity) {
        list<int> order;  // unused longest first, just used last
        unordered_map<int, list<int>::iterator> where;  // page -> its place in the list
        int faults = 0;
        for (int page : pages) {
            auto found = where.find(page);
            if (found != where.end()) {
                order.erase(found->second);
            } else {
                faults++;
                if ((int)order.size() == capacity) {
                    int oldest = order.front();
                    where.erase(oldest);
                    order.pop_front();
                }
            }
            order.push_back(page);
            where[page] = prev(order.end());
        }
        return faults;
    }
};
