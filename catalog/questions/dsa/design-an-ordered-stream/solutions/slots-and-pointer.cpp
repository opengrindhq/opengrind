#include <string>
#include <vector>
using namespace std;

class OrderedStream {
    int n;
    int nextId;
    vector<string> slots;  // slots[id] holds that id's value once it arrives
    vector<bool> filled;

public:
    OrderedStream(int n) : n(n), nextId(1), slots(n + 1), filled(n + 1, false) {}

    vector<string> insert(int idKey, string value) {
        slots[idKey] = value;
        filled[idKey] = true;
        vector<string> chunk;
        while (nextId <= n && filled[nextId]) {
            chunk.push_back(slots[nextId]);
            nextId++;
        }
        return chunk;
    }
};
