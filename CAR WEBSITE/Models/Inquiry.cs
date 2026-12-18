using System;
using System.Collections.Generic;

namespace CAR_WEBSITE.Models;

public partial class Inquiry
{
    public int InquiryId { get; set; }

    public int? CustomerId { get; set; }

    public int? CarId { get; set; }

    public int DealerId { get; set; }

    public string SenderName { get; set; } = null!;

    public string SenderEmail { get; set; } = null!;

    public string? SenderPhone { get; set; }

    public string Message { get; set; } = null!;

    public string? DealerReply { get; set; }

    public bool IsReplied { get; set; }

    public DateTime CreatedAt { get; set; }

    public virtual Car? Car { get; set; }

    public virtual CustomerProfile? Customer { get; set; }

    public virtual DealerProfile Dealer { get; set; } = null!;
}
