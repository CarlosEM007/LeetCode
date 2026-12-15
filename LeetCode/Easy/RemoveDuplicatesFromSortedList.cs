using LeetCode.Common;

namespace LeetCode.Easy
{

    public static class RemoveDuplicatesFromSortedList
    {
        // https://leetcode.com/problems/remove-duplicates-from-sorted-list/description/

        public static ListNode DeleteDuplicates(ListNode head)
        {
            if (head == null) return head;

            while (true)
            {
                if (head.next == null) return head;

                if (head.next.val == head.val)
                {
                    head.next = head.next.next;
                }
                else
                {
                    break;
                }
            }

            DeleteDuplicates(head.next);

            return head;
        }
    }
}