#include <sstream>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    bool isValidSerialization(string preorder) {
        vector<string> items;
        stringstream text(preorder);
        string item;
        while (getline(text, item, ',')) items.push_back(item);
        bool collapsed = true;
        while (collapsed && items.size() > 1) {
            collapsed = false;
            for (int i = 0; i + 2 < (int)items.size(); i++) {
                if (items[i] != "#" && items[i + 1] == "#" && items[i + 2] == "#") {
                    items.erase(items.begin() + i, items.begin() + i + 2);  // a leaf becomes one empty place: its last # stays
                    collapsed = true;
                    break;
                }
            }
        }
        return items.size() == 1 && items[0] == "#";
    }
};
