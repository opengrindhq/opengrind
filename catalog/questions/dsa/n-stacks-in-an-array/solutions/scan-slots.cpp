#include <vector>
using namespace std;

class NStacks {
public:
    NStacks(int n, int s) : slots(s), order(0) {}

    bool push(int x, int m) {
        for (int i = 0; i < (int)slots.size(); i++) {
            if (!slots[i].used) {
                slots[i] = {true, x, m, order};
                order++;
                return true;
            }
        }
        return false;
    }

    int pop(int m) {
        int best = -1;
        int bestOrder = -1;
        for (int i = 0; i < (int)slots.size(); i++) {
            const Slot& slot = slots[i];
            if (slot.used && slot.stack == m && slot.order > bestOrder) {
                best = i;
                bestOrder = slot.order;
            }
        }
        if (best == -1) return -1;
        int value = slots[best].value;
        slots[best].used = false;
        return value;
    }

private:
    // One slot: whether it holds a value, the value, its stack, and its push order.
    struct Slot {
        bool used = false;
        int value = 0;
        int stack = 0;
        int order = 0;
        Slot() {}
        Slot(bool used, int value, int stack, int order) : used(used), value(value), stack(stack), order(order) {}
    };
    vector<Slot> slots;
    int order;
};
